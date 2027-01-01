-- Luminarch: made from an Imbuing Crucible, Black Opal, Fire Opal and Sunstone. See Luminarch/TINKERING.md. Made by creature-tools/triple.py
DELETE FROM `weenie` WHERE `class_Id` = 4500431;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500431, 'lum4500431-armortripleimbuebag', 44, '2026-12-31 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500431, 1, 2048)
     , (4500431, 5, 100)
     , (4500431, 16, 524296)
     , (4500431, 19, 0)
     , (4500431, 33, 1)
     , (4500431, 93, 1044)
     , (4500431, 94, 33025)
     , (4500431, 105, 10)
     , (4500431, 170, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500431, 22, True)
     , (4500431, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500431, 1, 'Armor Triple Imbue Bag')
     , (4500431, 14, 'Use this on a melee weapon or a missile launcher in your pack. It must come from treasure and have no imbue yet. Nether casters take any triple imbue bag, but get no rending from this one.')
     , (4500431, 16, 'Imbues a weapon with Critical Strike, Crippling Blow and Armor Rending at once. The two critical hit effects are weaker than they would be alone. If it fails, the weapon is destroyed.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500431, 1, 33554817)
     , (4500431, 3, 536870932)
     , (4500431, 8, 100667436)
     , (4500431, 22, 872415275)
     , (4500431, 50, 100673303);
