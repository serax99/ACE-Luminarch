-- Luminarch: the exit of Resplendent Olthoi Mound, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500270;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500270, 'lum4500270-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500270, 1, 65536)
     , (4500270, 16, 32)
     , (4500270, 93, 3084)
     , (4500270, 111, 49)
     , (4500270, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500270, 1, True)
     , (4500270, 11, False)
     , (4500270, 12, True)
     , (4500270, 13, True)
     , (4500270, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500270, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500270, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500270, 1, 33554867)
     , (4500270, 2, 150994947)
     , (4500270, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500270, 2, 0x18B50030, 134.68, 181.53, 73.579, 0.19509, 0, 0, -0.980785);
