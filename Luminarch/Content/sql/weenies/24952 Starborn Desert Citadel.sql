-- Luminarch: the original portal to landblock 6148, now Starborn Desert Citadel. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 24952;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (24952, 'portallugiancitadelsdires', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (24952, 1, 65536)
     , (24952, 16, 32)
     , (24952, 93, 3084)
     , (24952, 111, 33)
     , (24952, 133, 4)
     , (24952, 45002, 105)
     , (24952, 45003, 800);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (24952, 1, True)
     , (24952, 11, False)
     , (24952, 12, True)
     , (24952, 13, True)
     , (24952, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (24952, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (24952, 1, 'Starborn Desert Citadel');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (24952, 1, 33555924)
     , (24952, 2, 150994947)
     , (24952, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (24952, 2, 0x61480152, 140, -130, 0, 1, 0, 0, 0);
