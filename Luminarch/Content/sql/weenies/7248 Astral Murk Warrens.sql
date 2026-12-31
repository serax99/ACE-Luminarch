-- Luminarch: the original portal to landblock 0102, now Astral Murk Warrens. Property 45002 is the enlightenments and 45003 the Creature augmentations a player needs. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 7248;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (7248, 'portalmossbandalu', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (7248, 1, 65536)
     , (7248, 16, 32)
     , (7248, 93, 3084)
     , (7248, 111, 33)
     , (7248, 133, 4)
     , (7248, 45002, 125)
     , (7248, 45003, 1040);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (7248, 1, True)
     , (7248, 11, False)
     , (7248, 12, True)
     , (7248, 13, True)
     , (7248, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (7248, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (7248, 1, 'Astral Murk Warrens');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (7248, 1, 33554867)
     , (7248, 2, 150994947)
     , (7248, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (7248, 2, 0x01020121, 40, -260, 0, 1, 0, 0, 0);
