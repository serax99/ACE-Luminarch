-- Luminarch: tinkering. Tourmaline had no use in the original game. See Luminarch/TINKERING.md
DELETE FROM `weenie` WHERE `class_Id` = 21082;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (21082, 'materialtourmaline', 44, '2027-01-01 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (21082, 1, 1073741824)
     , (21082, 3, 4)
     , (21082, 5, 100)
     , (21082, 8, 100)
     , (21082, 9, 0)
     , (21082, 11, 1)
     , (21082, 12, 1)
     , (21082, 13, 100)
     , (21082, 14, 100)
     , (21082, 15, 10)
     , (21082, 16, 524296)
     , (21082, 19, 10)
     , (21082, 33, 1)
     , (21082, 91, 100)
     , (21082, 93, 1044)
     , (21082, 94, 33025)
     , (21082, 131, 43)
     , (21082, 150, 103)
     , (21082, 151, 9);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (21082, 22, True)
     , (21082, 23, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (21082, 1, 'Salvaged Tourmaline')
     , (21082, 14, 'Apply a full bag of this material to a treasure-generated weapon or magic-casting implement in your pack to change the kind of damage it does to another one by chance. This can not fail, needs no skill and does not count as a tinker. It does not work on weapons that are imbued already, or that have no damage type of their own.')
     , (21082, 15, 'Chips of tourmaline material salvaged from old items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (21082, 1, 33554817)
     , (21082, 3, 536870932)
     , (21082, 6, 67111919)
     , (21082, 7, 268436430)
     , (21082, 8, 100667436)
     , (21082, 22, 872415275)
     , (21082, 50, 100673306);
