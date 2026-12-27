namespace ACE.Database.Models.World;

// Luminarch: variations
public partial class LandblockInstance
{
    /// <summary>
    /// For a portal placed in a variation: the variation it leads to.<para />
    /// This is a field because the world database doesn't have it: only properties are taken for columns, and converted to other formats.
    /// </summary>
    public int? PortalVariation;

    /// <summary>
    /// For a portal in a variation: the id of the milestone it asks for. null if it asks for none.
    /// </summary>
    public string PortalMilestone;
}
