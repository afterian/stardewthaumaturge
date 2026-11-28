using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewThaumaturge.Core;
using StardewValley;
using StardewValley.GameData.Objects;

namespace StardewThaumaturge.Content;

/// <summary>Adds the mod's items, letter and textures to the game, and the Wizard's first letter.</summary>
internal sealed class ContentEditor
{
    private readonly IModHelper helper;

    public ContentEditor(IModHelper helper)
    {
        this.helper = helper;
        helper.Events.Content.AssetRequested += OnAssetRequested;
        helper.Events.GameLoop.DayStarted += (_, _) => CheckLetter(Game1.player);
    }

    private string T(string key) => helper.Translation.Get(key);

    /// <summary>The mail text for the first letter: two items, then the title.</summary>
    public string LetterText() =>
        $"{T("mail.wizard.text")}%item id {Ids.QLens} 1 %%%item id {Ids.QAlmanac} 1 %%[#]{T("mail.wizard.title")}";

    /// <summary>Sends the Wizard's letter (for tomorrow) once the player has been in his tower.</summary>
    public bool CheckLetter(Farmer who)
    {
        if (!who.locationsVisited.Contains("WizardHouse") || who.hasOrWillReceiveMail(Ids.WizardMail))
            return false;
        who.mailForTomorrow.Add(Ids.WizardMail);
        return true;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        foreach (var sheet in ArtCatalog.All)
        {
            if (e.NameWithoutLocale.IsEquivalentTo(Ids.Texture(sheet.Name)))
            {
                e.LoadFromModFile<Texture2D>($"assets/sprites/{sheet.Name}.png", AssetLoadPriority.Exclusive);
                return;
            }
        }

        if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, ObjectData>().Data;
                data[Ids.Lens] = Item("SeersLens", "item.lens", ArtCatalog.SeersLens);
                data[Ids.Almanac] = Item("Almanac", "item.almanac", ArtCatalog.AlmanacItem);
            });
        }
        else if (e.NameWithoutLocale.IsEquivalentTo("Data/mail"))
        {
            e.Edit(asset => asset.AsDictionary<string, string>().Data[Ids.WizardMail] = LetterText());
        }
    }

    private ObjectData Item(string name, string key, ArtSheet sheet) => new()
    {
        Name = "Thaumaturge " + name,
        DisplayName = T(key + ".name"),
        Description = T(key + ".text"),
        Type = "Basic",
        Category = 0,
        Price = 0,
        Edibility = -300,
        Texture = Ids.Texture(sheet.Name),
        SpriteIndex = 0,
        CanBeGivenAsGift = false,
        CanBeTrashed = false,
        ExcludeFromShippingCollection = true,
    };
}
