-- Luminarch: the exit of Starborn Olthoi Nest, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500268;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500268, 'lum4500268-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500268, 1, 65536)
     , (4500268, 16, 32)
     , (4500268, 93, 3084)
     , (4500268, 111, 49)
     , (4500268, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500268, 1, True)
     , (4500268, 11, False)
     , (4500268, 12, True)
     , (4500268, 13, True)
     , (4500268, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500268, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500268, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500268, 1, 33554867)
     , (4500268, 2, 150994947)
     , (4500268, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500268, 2, 0x19B50036, 152.0, 139.0, 65.338, 1.0, 0, 0, -0.0);
