-- Luminarch: the original portal to landblock 0103, now Kindled Black Spawn Den. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7246;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7246, 'portalblackdrudgespawnsho', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7246, 1, 65536)
     , (7246, 16, 32)
     , (7246, 93, 3084)
     , (7246, 111, 33)
     , (7246, 133, 4)
     , (7246, 45002, 5)
     , (7246, 45003, 25);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7246, 1, True)
     , (7246, 11, False)
     , (7246, 12, True)
     , (7246, 13, True)
     , (7246, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7246, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7246, 1, 'Kindled Black Spawn Den');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7246, 1, 33555923)
     , (7246, 2, 150994947)
     , (7246, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7246, 2, 0x01030375, 100, -210, 0, 0.707107, 0, 0, -0.707107);
