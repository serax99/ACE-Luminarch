-- Luminarch: from our bosses of tier 6 and higher, to make a triple imbue bag. See Luminarch/TINKERING.md. Made by creature-tools/triple.py
DELETE FROM `weenie` WHERE `class_Id` = 4500430;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500430, 'lum4500430-imbuingcrucible', 44, '2026-12-31 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500430, 1, 2048)
     , (4500430, 5, 10)
     , (4500430, 11, 100)
     , (4500430, 12, 1)
     , (4500430, 13, 10)
     , (4500430, 15, 0)
     , (4500430, 16, 524296)
     , (4500430, 19, 0)
     , (4500430, 33, 1)
     , (4500430, 93, 1044)
     , (4500430, 94, 1073741952);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500430, 22, True)
     , (4500430, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500430, 1, 'Imbuing Crucible')
     , (4500430, 14, 'Use this on a full bag of the salvage for the kind of rending you want. You also need a full bag of Black Opal and one of Fire Opal in your pack. Each foolproof one makes success more likely.')
     , (4500430, 16, 'Only the mightiest lords own one. It melts three kinds of salvage into one bag, which imbues a weapon with Critical Strike, Crippling Blow and a kind of rending at once.')
     , (4500430, 20, 'Imbuing Crucibles');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500430, 1, 33555966)
     , (4500430, 3, 536870932)
     , (4500430, 8, 100674472)
     , (4500430, 22, 872415275);
