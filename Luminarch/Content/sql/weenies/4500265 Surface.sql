-- Luminarch: the exit of Searing Tusker Cave, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500265;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500265, 'lum4500265-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500265, 1, 65536)
     , (4500265, 16, 32)
     , (4500265, 93, 3084)
     , (4500265, 111, 49)
     , (4500265, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500265, 1, True)
     , (4500265, 11, False)
     , (4500265, 12, True)
     , (4500265, 13, True)
     , (4500265, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500265, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500265, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500265, 1, 33554867)
     , (4500265, 2, 150994947)
     , (4500265, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500265, 2, 0xED71002C, 132.0, 95.0, 19.005, 1.0, 0, 0, -0.0);
