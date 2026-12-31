-- Luminarch: the original portal to landblock 02F7, now Sunforged Sclavus Cathedral. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7285;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7285, 'portalsclavuscathedralgha', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7285, 1, 65536)
     , (7285, 16, 32)
     , (7285, 93, 3084)
     , (7285, 111, 33)
     , (7285, 133, 4)
     , (7285, 45002, 85)
     , (7285, 45003, 600);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7285, 1, True)
     , (7285, 11, False)
     , (7285, 12, True)
     , (7285, 13, True)
     , (7285, 14, True)
     , (7285, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7285, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7285, 1, 'Sunforged Sclavus Cathedral');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7285, 1, 33554867)
     , (7285, 2, 150994947)
     , (7285, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7285, 2, 0x02F703FA, 110, -320, 0, 0.707107, 0, 0, -0.707107);
