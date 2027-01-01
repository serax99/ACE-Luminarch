-- Luminarch: made from an Imbuing Crucible, Black Opal, Fire Opal and Aquamarine. See Luminarch/TINKERING.md. Made by creature-tools/triple.py
DELETE FROM `weenie` WHERE `class_Id` = 4500434;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500434, 'lum4500434-coldtripleimbuebag', 44, '2026-12-31 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500434, 1, 2048)
     , (4500434, 5, 100)
     , (4500434, 16, 524296)
     , (4500434, 19, 0)
     , (4500434, 33, 1)
     , (4500434, 93, 1044)
     , (4500434, 94, 33025)
     , (4500434, 105, 10)
     , (4500434, 170, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500434, 22, True)
     , (4500434, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500434, 1, 'Cold Triple Imbue Bag')
     , (4500434, 14, 'Use this on a weapon or caster that does cold damage, or has no damage type of its own, in your pack. It must come from treasure and have no imbue yet. Nether casters take any triple imbue bag, but get no rending from this one.')
     , (4500434, 16, 'Imbues a weapon with Critical Strike, Crippling Blow and Cold Rending at once. The two critical hit effects are weaker than they would be alone. If it fails, the weapon is destroyed.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500434, 1, 33554817)
     , (4500434, 3, 536870932)
     , (4500434, 8, 100667436)
     , (4500434, 22, 872415275)
     , (4500434, 50, 100673262);
