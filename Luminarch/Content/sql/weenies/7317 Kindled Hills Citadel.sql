-- Luminarch: the original portal to landblock 02F0, now Kindled Hills Citadel. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/citadel.py
DELETE FROM `weenie` WHERE `class_Id` = 7317;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7317, 'portallugiancitadelalu', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7317, 1, 65536)
     , (7317, 16, 32)
     , (7317, 93, 3084)
     , (7317, 111, 33)
     , (7317, 133, 4)
     , (7317, 45002, 5)
     , (7317, 45003, 25);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7317, 1, True)
     , (7317, 11, False)
     , (7317, 12, True)
     , (7317, 13, True)
     , (7317, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7317, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7317, 1, 'Kindled Hills Citadel');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7317, 1, 33555923)
     , (7317, 2, 150994947)
     , (7317, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7317, 2, 0x02F00152, 140, -130, 0, 1, 0, 0, 0);
