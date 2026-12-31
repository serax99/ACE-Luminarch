-- Luminarch: the exit of Gleaming Tusker Lodge, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500263;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500263, 'lum4500263-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500263, 1, 65536)
     , (4500263, 16, 32)
     , (4500263, 93, 3084)
     , (4500263, 111, 49)
     , (4500263, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500263, 1, True)
     , (4500263, 11, False)
     , (4500263, 12, True)
     , (4500263, 13, True)
     , (4500263, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500263, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500263, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500263, 1, 33554867)
     , (4500263, 2, 150994947)
     , (4500263, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500263, 2, 0xF171003F, 168.0, 151.0, 14.005, 1.0, 0, 0, -0.0);
