namespace AllaganItemSearch.ItemRenderers;

public class ItemGardeningCrossbreedSourceUseRenderer : ItemGardeningCrossbreedSourceRenderer
{
    public override RendererType RendererType => RendererType.Use;
    public override string SingularName => Loc.T("Gardening Crossbreed Seed");
    public override string HelpText => Loc.T("Is this item part of a crossbreed when gardening?");
}
