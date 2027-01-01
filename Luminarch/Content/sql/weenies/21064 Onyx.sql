-- Luminarch: tinkering. Onyx had no use in the original game. See Luminarch/TINKERING.md
DELETE FROM `weenie` WHERE `class_Id` = 21064;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (21064, 'materialonyx', 44, '2027-01-01 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (21064, 1, 1073741824)
     , (21064, 3, 4)
     , (21064, 5, 100)
     , (21064, 8, 100)
     , (21064, 9, 0)
     , (21064, 11, 1)
     , (21064, 12, 1)
     , (21064, 13, 100)
     , (21064, 14, 100)
     , (21064, 15, 10)
     , (21064, 16, 524296)
     , (21064, 19, 10)
     , (21064, 33, 1)
     , (21064, 91, 100)
     , (21064, 93, 1044)
     , (21064, 94, 33025)
     , (21064, 131, 32)
     , (21064, 150, 103)
     , (21064, 151, 9);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (21064, 22, True)
     , (21064, 23, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (21064, 1, 'Salvaged Onyx')
     , (21064, 14, 'Apply this material to a treasure-generated magic-casting implement that does nether damage, or has no damage type of its own, to imbue the target with Nether Rending. Nether Rending gives it the ability to make its opponent vulnerable to nether attacks. The amount of vulnerability depends on the skill of the wielder. This effect does not stack with Vulnerability spells.')
     , (21064, 15, 'Chips of onyx material salvaged from old items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (21064, 1, 33554817)
     , (21064, 3, 536870932)
     , (21064, 6, 67111919)
     , (21064, 7, 268436430)
     , (21064, 8, 100667436)
     , (21064, 22, 872415275)
     , (21064, 50, 100673287);
