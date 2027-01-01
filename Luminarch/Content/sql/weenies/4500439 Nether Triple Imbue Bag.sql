-- Luminarch: made from an Imbuing Crucible, Black Opal, Fire Opal and Onyx. See Luminarch/TINKERING.md. Made by creature-tools/triple.py
DELETE FROM `weenie` WHERE `class_Id` = 4500439;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500439, 'lum4500439-nethertripleimbuebag', 44, '2026-12-31 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500439, 1, 2048)
     , (4500439, 5, 100)
     , (4500439, 16, 524296)
     , (4500439, 19, 0)
     , (4500439, 33, 1)
     , (4500439, 93, 1044)
     , (4500439, 94, 33025)
     , (4500439, 105, 10)
     , (4500439, 170, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500439, 22, True)
     , (4500439, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500439, 1, 'Nether Triple Imbue Bag')
     , (4500439, 14, 'Use this on a caster that does nether damage, or has no damage type of its own, in your pack. It must come from treasure and have no imbue yet.')
     , (4500439, 16, 'Imbues a weapon with Critical Strike, Crippling Blow and Nether Rending at once. The two critical hit effects are weaker than they would be alone. If it fails, the weapon is destroyed.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500439, 1, 33554817)
     , (4500439, 3, 536870932)
     , (4500439, 8, 100667436)
     , (4500439, 22, 872415275)
     , (4500439, 50, 100673287);
