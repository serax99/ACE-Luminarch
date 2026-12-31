-- Luminarch: the original portal to landblock 0104, now Incandescent Black Spawn Den. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7244;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7244, 'portalblackdrudgespawngha', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7244, 1, 65536)
     , (7244, 16, 32)
     , (7244, 93, 3084)
     , (7244, 111, 49)
     , (7244, 133, 4)
     , (7244, 45002, 60)
     , (7244, 45003, 375);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7244, 1, True)
     , (7244, 11, False)
     , (7244, 12, True)
     , (7244, 13, True)
     , (7244, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7244, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7244, 1, 'Incandescent Black Spawn Den');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7244, 1, 33555923)
     , (7244, 2, 150994947)
     , (7244, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7244, 2, 0x01040375, 100, -210, 0, 0.707107, 0, 0, -0.707107);
