-- Luminarch: the portal to the easy dungeon of the week. The server places it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500462;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500462, 'lum4500462-forgottenwayeasy', 7, '2027-01-02 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500462, 1, 65536)
     , (4500462, 16, 32)
     , (4500462, 93, 3084)
     , (4500462, 111, 49)
     , (4500462, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500462, 1, True)
     , (4500462, 11, False)
     , (4500462, 12, True)
     , (4500462, 13, True)
     , (4500462, 14, True)
     , (4500462, 15, True)
     , (4500462, 19, True)
     , (4500462, 88, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500462, 39, 1.15)
     , (4500462, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500462, 1, 'Forgotten Way')
     , (4500462, 16, 'The smoke turns slowly, and something behind it remembers you. What lies beyond is not quite the place that others know.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500462, 1, 33556733)
     , (4500462, 2, 150994947)
     , (4500462, 8, 100667499);
