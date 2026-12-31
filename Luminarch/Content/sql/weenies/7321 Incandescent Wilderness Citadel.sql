-- Luminarch: the original portal to landblock 02F2, now Incandescent Wilderness Citadel. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7321;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7321, 'portallugiancitadelsho', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7321, 1, 65536)
     , (7321, 16, 32)
     , (7321, 93, 3084)
     , (7321, 111, 33)
     , (7321, 133, 4)
     , (7321, 45002, 60)
     , (7321, 45003, 375);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7321, 1, True)
     , (7321, 11, False)
     , (7321, 12, True)
     , (7321, 13, True)
     , (7321, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7321, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7321, 1, 'Incandescent Wilderness Citadel');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7321, 1, 33555926)
     , (7321, 2, 150994947)
     , (7321, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7321, 2, 0x02F20152, 140, -130, 0, 1, 0, 0, 0);
