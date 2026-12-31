-- Luminarch: the original portal to landblock 02F6, now Gleaming Sclavus Cathedral. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7287;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7287, 'portalsclavuscathedralalu', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7287, 1, 65536)
     , (7287, 16, 32)
     , (7287, 93, 3084)
     , (7287, 111, 33)
     , (7287, 133, 4)
     , (7287, 45002, 15)
     , (7287, 45003, 75);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7287, 1, True)
     , (7287, 11, False)
     , (7287, 12, True)
     , (7287, 13, True)
     , (7287, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7287, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7287, 1, 'Gleaming Sclavus Cathedral');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7287, 1, 33554867)
     , (7287, 2, 150994947)
     , (7287, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7287, 2, 0x02F603FA, 110, -320, 0, 0.707107, 0, 0, -0.707107);
