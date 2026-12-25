using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace DataFiller.Generation;

partial class EntityGenerator
{
  private sealed class OffsetController
  {
    private int _tabsCount;
    private string? _offset = null;

    public OffsetController(int tabsCount)
    {
      _tabsCount = tabsCount;
    }

    public string Offset => _offset ?? (_offset = new string('\t', _tabsCount));

    public void Increase()
    {
      _tabsCount++;
      _offset = null;
    }

    public void Decrease()
    {
      _tabsCount--;
      _offset = null;
    }
  }
}

