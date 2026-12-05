OdkrecTo - zolty highlight sprite'ow (URP 2D, Unity 6.3 / URP 17.3)

1. Przeciagnij Assets/Materials/SpriteHighlightYellow.mat do pola Material
   na komponencie SpriteRenderer wybranego obiektu.
2. Outline Color zmienia kolor. Outline Width ustawia grubosc w pikselach
   tekstury (nie ekranu). Highlight Strength: 0 = wylaczony, 1 = wlaczony.
3. Zewnetrzny outline wymaga przezroczystego marginesu co najmniej takiego
   jak grubosc obrysu. W imporcie tekstury ustaw Mesh Type = Full Rect.
   Przy sprite sheetach margines musi nalezec do prostokata danego sprite'a.
   Shader nie powieksza geometrii i nie zmienia importu istniejacych grafik.
4. Sprite zachowuje oswietlenie URP 2D; obrys ma niezalezny, jasny kolor.
   Flip X/Y, SpriteRenderer Color i jego alpha sa obslugiwane.
5. Przy Sprite Atlas zachowaj przezroczysty padding wiekszy od szerokosci
   obrysu i wylacz tight packing oraz rotation. Grubosc odnosi sie do
   pikseli wynikowej tekstury atlasu. Bez paddingu moze probkowac sasiadow.

Sterowanie pojedynczym obiektem bez zmieniania wspolnego materialu:

var block = new MaterialPropertyBlock();
spriteRenderer.GetPropertyBlock(block);
block.SetFloat("_OutlineEnabled", highlighted ? 1f : 0f);
spriteRenderer.SetPropertyBlock(block);

Nowe assety sa niezalezne. Nie zmieniono scen, prefabow ani ClueObject.
