-- Luminarch: the portal to the hard dungeon of the week. The server places it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500464;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500464, 'lum4500464-forgottenwayhard', 7, '2027-01-02 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500464, 1, 65536)
     , (4500464, 16, 32)
     , (4500464, 93, 3084)
     , (4500464, 111, 49)
     , (4500464, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500464, 1, True)
     , (4500464, 11, False)
     , (4500464, 12, True)
     , (4500464, 13, True)
     , (4500464, 14, True)
     , (4500464, 15, True)
     , (4500464, 19, True)
     , (4500464, 88, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500464, 39, 1.15)
     , (4500464, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500464, 1, 'Forgotten Way')
     , (4500464, 16, 'The smoke turns slowly, and something behind it remembers you. What lies beyond is not quite the place that others know.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500464, 1, 33558570)
     , (4500464, 2, 150994947)
     , (4500464, 8, 100667499);
