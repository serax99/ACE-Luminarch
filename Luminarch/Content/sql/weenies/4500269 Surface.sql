-- Luminarch: the exit of Astral Tusker Habitat, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500269;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500269, 'lum4500269-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500269, 1, 65536)
     , (4500269, 16, 32)
     , (4500269, 93, 3084)
     , (4500269, 111, 49)
     , (4500269, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500269, 1, True)
     , (4500269, 11, False)
     , (4500269, 12, True)
     , (4500269, 13, True)
     , (4500269, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500269, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500269, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500269, 1, 33554867)
     , (4500269, 2, 150994947)
     , (4500269, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500269, 2, 0xF4710017, 67.0, 156.0, 62.005, 0.707107, 0, 0, -0.707107);
