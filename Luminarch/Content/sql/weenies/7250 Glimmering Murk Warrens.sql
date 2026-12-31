-- Luminarch: the original portal to landblock 0101, now Glimmering Murk Warrens. Property 86 is the level a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7250;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7250, 'portalmossbandgha', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7250, 1, 65536)
     , (7250, 16, 32)
     , (7250, 86, 235)
     , (7250, 93, 3084)
     , (7250, 111, 33)
     , (7250, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7250, 1, True)
     , (7250, 11, False)
     , (7250, 12, True)
     , (7250, 13, True)
     , (7250, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7250, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7250, 1, 'Glimmering Murk Warrens');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7250, 1, 33554867)
     , (7250, 2, 150994947)
     , (7250, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7250, 2, 0x01010121, 40, -260, 0, 1, 0, 0, 0);
