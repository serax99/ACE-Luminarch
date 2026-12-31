-- Luminarch: the exit of Blazing Crumbling Empyrean Mansion, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500264;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500264, 'lum4500264-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500264, 1, 65536)
     , (4500264, 16, 32)
     , (4500264, 93, 3084)
     , (4500264, 111, 49)
     , (4500264, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500264, 1, True)
     , (4500264, 11, False)
     , (4500264, 12, True)
     , (4500264, 13, True)
     , (4500264, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500264, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500264, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500264, 1, 33554867)
     , (4500264, 2, 150994947)
     , (4500264, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500264, 2, 0x19B80038, 155.05, 183.05, 103.672, 0.382683, 0, 0, 0.92388);
