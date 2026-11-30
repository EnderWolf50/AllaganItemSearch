using System;

using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Sheets;

using Dalamud.Interface.Utility.Raii;

using Dalamud.Bindings.ImGui;

namespace AllaganItemSearch.ItemRenderers;

public class ItemCompanyCraftDraftSourceRenderer : ItemInfoRenderer<ItemCompanyCraftDraftSource>
{
    private readonly ItemSheet itemSheet;

    public ItemCompanyCraftDraftSourceRenderer(ItemSheet itemSheet)
    {
        this.itemSheet = itemSheet;
    }

    public override RendererType RendererType => RendererType.Use;

    public override ItemInfoType Type => ItemInfoType.CompanyCraftDraft;

    public override string SingularName => Loc.T("Company Craft Prototype");

    public override string HelpText => Loc.T("Is this item used in the creation of a company craft prototype?");

    public override bool ShouldGroup => true;

    public override Action<ItemSource> DrawTooltip => source =>
    {
        var asSource = this.AsSource(source);
        ImGui.Text($"Name: {asSource.CompanyCraftDraft.Value.Name.ExtractText()}");
        ImGui.Text("Ingredients:");
        using (ImRaii.PushIndent())
        {
            for (var index = 0; index < asSource.CompanyCraftDraft.Value.RequiredItem.Count; index++)
            {
                var ingredient = asSource.CompanyCraftDraft.Value.RequiredItem[index];
                var quantity = asSource.CompanyCraftDraft.Value.RequiredItemCount[index];
                if (ingredient.RowId == 0)
                {
                    continue;
                }

                var item = this.itemSheet.GetRow(ingredient.RowId);

                ImGui.Text($"{item.NameString} x {quantity}");
            }
        }
    };

    public override Func<ItemSource, string> GetName => source =>
    {
        var asSource = this.AsSource(source);
        return asSource.CompanyCraftDraft.Value.Name.ExtractText();
    };

    public override Func<ItemSource, int> GetIcon => source => Icons.DraftBook;
}
