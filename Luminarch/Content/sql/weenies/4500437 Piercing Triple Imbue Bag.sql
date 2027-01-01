-- Luminarch: made from an Imbuing Crucible, Black Opal, Fire Opal and Black Garnet. See Luminarch/TINKERING.md. Made by creature-tools/triple.py
DELETE FROM `weenie` WHERE `class_Id` = 4500437;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500437, 'lum4500437-piercingtripleimbuebag', 44, '2026-12-31 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500437, 1, 2048)
     , (4500437, 5, 100)
     , (4500437, 16, 524296)
     , (4500437, 19, 0)
     , (4500437, 33, 1)
     , (4500437, 93, 1044)
     , (4500437, 94, 33025)
     , (4500437, 105, 10)
     , (4500437, 170, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500437, 22, True)
     , (4500437, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500437, 1, 'Piercing Triple Imbue Bag')
     , (4500437, 14, 'Use this on a weapon or caster that does piercing damage, or has no damage type of its own, in your pack. It must come from treasure and have no imbue yet. Nether casters take any triple imbue bag, but get no rending from this one.')
     , (4500437, 16, 'Imbues a weapon with Critical Strike, Crippling Blow and Piercing Rending at once. The two critical hit effects are weaker than they would be alone. If it fails, the weapon is destroyed.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500437, 1, 33554817)
     , (4500437, 3, 536870932)
     , (4500437, 8, 100667436)
     , (4500437, 22, 872415275)
     , (4500437, 50, 100673264);
