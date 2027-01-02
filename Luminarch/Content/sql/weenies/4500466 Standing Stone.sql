-- Luminarch: one of the stones around the portal of a dungeon of the week. The server places them. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500466;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500466, 'lum4500466-standingstoneb', 1, '2027-01-02 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500466, 1, 128)
     , (4500466, 16, 1)
     , (4500466, 19, 0)
     , (4500466, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500466, 1, True)
     , (4500466, 11, False)
     , (4500466, 13, False)
     , (4500466, 14, True)
     , (4500466, 19, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500466, 39, 1.0);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500466, 1, 'Standing Stone');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500466, 1, 33555317)
     , (4500466, 8, 100670227);
