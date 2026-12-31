-- Luminarch: the original portal to landblock 02F1, now Blazing Ridge Citadel. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7319;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7319, 'portallugiancitadelgha', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7319, 1, 65536)
     , (7319, 16, 32)
     , (7319, 93, 3084)
     , (7319, 111, 33)
     , (7319, 133, 4)
     , (7319, 45002, 28)
     , (7319, 45003, 150);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7319, 1, True)
     , (7319, 11, False)
     , (7319, 12, True)
     , (7319, 13, True)
     , (7319, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7319, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7319, 1, 'Blazing Ridge Citadel');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7319, 1, 33555926)
     , (7319, 2, 150994947)
     , (7319, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7319, 2, 0x02F10152, 140, -130, 0, 1, 0, 0, 0);
