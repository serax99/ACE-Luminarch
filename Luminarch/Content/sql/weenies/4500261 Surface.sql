-- Luminarch: the exit of Glimmering Tusker Burrow, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500261;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500261, 'lum4500261-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500261, 1, 65536)
     , (4500261, 16, 32)
     , (4500261, 93, 3084)
     , (4500261, 111, 49)
     , (4500261, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500261, 1, True)
     , (4500261, 11, False)
     , (4500261, 12, True)
     , (4500261, 13, True)
     , (4500261, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500261, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500261, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500261, 1, 33554867)
     , (4500261, 2, 150994947)
     , (4500261, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500261, 2, 0xF1730015, 51.0, 112.0, 36.672, 0.707107, 0, 0, -0.707107);
