-- Luminarch: the exit of Sunforged Tusker Cavern, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500267;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500267, 'lum4500267-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500267, 1, 65536)
     , (4500267, 16, 32)
     , (4500267, 93, 3084)
     , (4500267, 111, 49)
     , (4500267, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500267, 1, True)
     , (4500267, 11, False)
     , (4500267, 12, True)
     , (4500267, 13, True)
     , (4500267, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500267, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500267, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500267, 1, 33554867)
     , (4500267, 2, 150994947)
     , (4500267, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500267, 2, 0xEF6D003C, 175.0, 72.0, 12.005, 0.707107, 0, 0, -0.707107);
