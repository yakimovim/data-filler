using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Build;
using Cake.Common.Tools.DotNet.Restore;
using Cake.Common.Tools.DotNet.Test;
using Cake.Core;
using Cake.Core.Diagnostics;
using Cake.Core.IO;
using Cake.Frosting;
using System;
using System.IO;
using System.Threading.Tasks;

public static class Program
{
  public static int Main(string[] args)
  {
    return new CakeHost()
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

[TaskName("Information")]
public sealed class InfoTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.Log.Information($"Root directory: {context.RootDirectory}");
    context.Log.Information($"Solution: {context.Solution}");
    context.Log.Information($"Configuration: {context.MsBuildConfiguration}");
  }
}

[TaskName("Cleanup directories")]
public sealed class CleanupTask : FrostingTask<BuildContext>
{
  public override void Run(BuildContext context)
  {
    context.DeleteDirectories(context.GetDirectories($"{context.RootDirectory.FullPath}/DataFiller*/bin"), new DeleteDirectorySettings { Force = true, Recursive = true });
    context.DeleteDirectories(context.GetDirectories($"{context.RootDirectory.FullPath}/DataFiller*/obj"), new DeleteDirectorySettings { Force = true, Recursive = true });

    context.CleanDirectory(context.OutputDirectory);
  }
}

[TaskName("Restore NuGet packages")]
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

[TaskName("Build code")]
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

[TaskName("Run tests")]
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
          .Append("--report-trx")
          .Append("--report-trx-filename")
          .AppendQuoted("test-results.trx")
      });
  }
}

[TaskName("Default")]
[TaskDescription("Build pipeline")]
[IsDependentOn(typeof(InfoTask))]
[IsDependentOn(typeof(TestsTask))]
public class DefaultTask : FrostingTask
{
}
