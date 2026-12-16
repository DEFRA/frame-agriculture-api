using FrameAgricultureApi.Core.DataDto;

namespace FrameAgricultureApi.Core.Lookups;

/// <summary>Provides physical and climate reference values independently of storage.</summary>
public interface IPhysicalLookup
{
    PhysicalData GetByCell(int cell);
}