-- Luminarch: the portal to the middle dungeon of the week. The server places it. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500463;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500463, 'lum4500463-forgottenwaymiddle', 7, '2027-01-02 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500463, 1, 65536)
     , (4500463, 16, 32)
     , (4500463, 93, 3084)
     , (4500463, 111, 49)
     , (4500463, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500463, 1, True)
     , (4500463, 11, False)
     , (4500463, 12, True)
     , (4500463, 13, True)
     , (4500463, 14, True)
     , (4500463, 15, True)
     , (4500463, 19, True)
     , (4500463, 88, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500463, 39, 1.15)
     , (4500463, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500463, 1, 'Forgotten Way')
     , (4500463, 16, 'The smoke turns slowly, and something behind it remembers you. What lies beyond is not quite the place that others know.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500463, 1, 33558569)
     , (4500463, 2, 150994947)
     , (4500463, 8, 100667499);
