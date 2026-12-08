# The PictureFrame override (not in this repository)

Artist Bonus also needs `Mods/UserCode/Items/PictureFrame.override.cs`. That file is a copy of Eco's own
`__core__/Items/PictureFrame.cs` (Copyright Strange Loop Games, all rights reserved), so it is **not** published here.
It is included in the mod.io download: https://mod.io/g/eco/m/artist-bonus

To make it yourself for your Eco version: copy `__core__/Items/PictureFrame.cs` to `Mods/UserCode/Items/PictureFrame.override.cs`
and change only these two lines in the `PictureFrameObject` class (marked `//ARTIST BONUS`):

```csharp
float     IHasDynamicHomeFurnishingValue.DynamicFurnishingValue => this.GetComponent<PictureFrameComponent>().CalcArtValue * global::ArtistBonus.ArtistBonusLogic.Multiplier(this, out _);     //ARTIST BONUS
LocString IHasDynamicHomeFurnishingValue.DynamicFurnishingTitle => global::ArtistBonus.ArtistBonusLogic.Title(this, this.CachedSettlementAtPos != null ? Localizer.Do($"Artwork Value in {this.CachedSettlementAtPos.MarkedUpName}") : Localizer.DoStr("Artwork Value")); //ARTIST BONUS
```
