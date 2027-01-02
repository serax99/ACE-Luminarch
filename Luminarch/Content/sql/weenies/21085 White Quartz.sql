-- Luminarch: tinkering. White Quartz had no use in the original game. See Luminarch/TINKERING.md
DELETE FROM `weenie` WHERE `class_Id` = 21085;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (21085, 'materialwhitequartz', 44, '2027-01-01 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (21085, 1, 1073741824)
     , (21085, 3, 4)
     , (21085, 5, 100)
     , (21085, 8, 100)
     , (21085, 9, 0)
     , (21085, 11, 1)
     , (21085, 12, 1)
     , (21085, 13, 100)
     , (21085, 14, 100)
     , (21085, 15, 10)
     , (21085, 16, 524296)
     , (21085, 19, 10)
     , (21085, 33, 1)
     , (21085, 91, 100)
     , (21085, 93, 1044)
     , (21085, 94, 33039)
     , (21085, 131, 46)
     , (21085, 150, 103)
     , (21085, 151, 9);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (21085, 22, True)
     , (21085, 23, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (21085, 1, 'Salvaged White Quartz')
     , (21085, 14, 'Apply a full bag of this material to a treasure-generated weapon, magic-casting implement, armor, clothing or jewelry in your pack to lower its workmanship by 1, which makes every later tinker easier. The workmanship of the salvage must be at least that of the item. This needs no skill and does not count as a tinker, but it can destroy the item.')
     , (21085, 15, 'Chips of white quartz material salvaged from old items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (21085, 1, 33554817)
     , (21085, 3, 536870932)
     , (21085, 6, 67111919)
     , (21085, 7, 268436430)
     , (21085, 8, 100667436)
     , (21085, 22, 872415275)
     , (21085, 50, 100673309);
