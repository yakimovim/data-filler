using Cake.Common.Build;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Build;
using Cake.Common.Tools.DotNet.NuGet.Push;
using Cake.Common.Tools.DotNet.Pack;
using Cake.Common.Tools.DotNet.Restore;
using Cake.Common.Tools.DotNet.Test;
using Cake.Common.Tools.ReportGenerator;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Frosting;
using System;
using System.IO;
using System.Linq;

public static class Program
{
  public static int Main(string[] args)
  {
    return new CakeHost()
        .InstallTool(new Uri("nuget:?package=ReportGenerator&version=5.6.5"))
        .UseContext<BuildContext>()
        .Run(args);
  }
}

public class BuildContext : FrostingContext
{
  public DirectoryPath RootDirectory { get; }
  public DirectoryPath OutputDirectory { get; }
  public FilePath Solution { get; }
  public DotNetVerbosity Verbosity { get; } = DotNetVerbosity.Quiet;
  public string MsBuildConfiguration { get; set; }

  public BuildContext(ICakeContext context)
      : base(context)
  {
    RootDirectory = FindRootDirectory() ?? context.Environment.WorkingDirectory;
    OutputDirectory = RootDirectory + context.Directory("output");
    Solution = RootDirectory + context.File("DataFiller.slnx");
    MsBuildConfiguration = context.Arguments.GetArgument("configuration") ?? "Release";
  }

  private static DirectoryPath? FindRootDirectory()
  {
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null)
    {
      if (File.Exists(System.IO.Path.Combine(dir.FullName, "build.ps1")))
      {
        return new DirectoryPath(dir.FullName);
      }
      dir = dir.Parent;
    }
    return null;
  }
}

[TaskName("Info")]
public sealed class InfoTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.Log.Information($"Root directory: {context.RootDirectory}");
    context.Log.Information($"Solution: {context.Solution}");
    context.Log.Information($"Configuration: {context.MsBuildConfiguration}");
  }
}

[TaskName("Cleanup")]
public sealed class CleanupTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DeleteDirectories(context.GetDirectories($"{context.RootDirectory.FullPath}/DataFiller*/bin"), new DeleteDirectorySettings { Force = true, Recursive = true });
    context.DeleteDirectories(context.GetDirectories($"{context.RootDirectory.FullPath}/DataFiller*/obj"), new DeleteDirectorySettings { Force = true, Recursive = true });

    context.CleanDirectory(context.OutputDirectory);
  }
}

[TaskName("Restore")]
[IsDependentOn(typeof(CleanupTask))]
public sealed class RestoreNuGetsTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DotNetRestore(
      context.Solution.FullPath,
      new DotNetRestoreSettings
      {
        Verbosity = context.Verbosity,
      });
  }
}

[TaskName("Build")]
[IsDependentOn(typeof(RestoreNuGetsTask))]
public sealed class BuildTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DotNetBuild(
      context.Solution.FullPath,
      new DotNetBuildSettings
      {
        Configuration = context.MsBuildConfiguration,
        NoRestore = true,
        Verbosity = context.Verbosity,
      });
  }
}

[TaskName("Tests")]
[IsDependentOn(typeof(BuildTask))]
public sealed class TestsTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DotNetTest(
      context.Solution.FullPath,
      new DotNetTestSettings
      {
        Configuration = context.MsBuildConfiguration,
        NoRestore = true,
        NoBuild = true,
        Verbosity = context.Verbosity,
        ResultsDirectory = context.OutputDirectory,
        ArgumentCustomization = args => args
          .Append("--coverage")
          .AppendSwitch("--coverage-output-format", "cobertura")
          .Append("--report-trx")
          .Append("--report-trx-filename")
          .AppendQuoted("test-results.trx")
      });
  }
}

[TaskName("CodeCoverageReport")]
[IsDependentOn(typeof(TestsTask))]
public sealed class CodeCoverageReport : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    var coverageFiles = context.GetFiles($"{context.OutputDirectory}/**/*.cobertura.xml");

    context.ReportGenerator(
      coverageFiles,
      $"{context.OutputDirectory}/CodeCoverage",
      new ReportGeneratorSettings
      {
        ReportTypes = [ReportGeneratorReportType.HtmlSummary],
        Verbosity = ReportGeneratorVerbosity.Error
      }
    );

    if (context.AppVeyor().IsRunningOnAppVeyor)
    {
      context.AppVeyor().UploadArtifact($"{context.OutputDirectory}/CodeCoverage/index.html");
    }  
  }
}

[TaskName("Pack")]
[IsDependentOn(typeof(CodeCoverageReport))]
public sealed class PackTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DotNetPack(
      context.RootDirectory + context.Directory("DataFiller") + context.File("DataFiller.csproj"),
      new DotNetPackSettings
      {
        Configuration = context.MsBuildConfiguration,
        IncludeSource = false,
        IncludeSymbols = false,
        NoRestore = true,
        NoBuild = true,
        Verbosity = context.Verbosity,
        OutputDirectory = context.OutputDirectory
      });
  }
}

[TaskName("PublishToMyGet")]
[IsDependentOn(typeof(PackTask))]
public sealed class PublishNuGetToMyGet : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    var apiKey = Environment.GetEnvironmentVariable("MyGetApiKey");

    if (string.IsNullOrWhiteSpace(apiKey))
    {
      context.Log.Warning("Unable to find MyGet API Key");
      return;
    }

    var nuGetPackage = context.GetFiles($"{context.OutputDirectory.FullPath}/*.nupkg").SingleOrDefault();

    if (nuGetPackage is null)
    {
      context.Log.Error("Unable to find NuGet package file");
      return;
    }

    context.DotNetNuGetPush(
      nuGetPackage,
      new DotNetNuGetPushSettings
      {
        ApiKey = apiKey,
        Source = "https://www.myget.org/F/ivani/api/v2/package"
      }
    );
  }
}

[TaskName("Default")]
[TaskDescription("Build pipeline")]
[IsDependentOn(typeof(InfoTask))]
[IsDependentOn(typeof(PublishNuGetToMyGet))]
public class DefaultTask : FrostingTask
{
}
