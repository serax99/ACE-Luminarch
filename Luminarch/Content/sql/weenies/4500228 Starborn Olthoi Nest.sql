-- Luminarch: leads to our version of this dungeon, landblock 0282 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500228;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500228, 'lum4500228-starbornolthoinest', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500228, 1, 65536)
     , (4500228, 16, 32)
     , (4500228, 93, 3084)
     , (4500228, 111, 49)
     , (4500228, 133, 4)
     , (4500228, 45001, 2)
     , (4500228, 45002, 105)
     , (4500228, 45003, 800);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500228, 1, True)
     , (4500228, 11, False)
     , (4500228, 12, True)
     , (4500228, 13, True)
     , (4500228, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500228, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500228, 1, 'Starborn Olthoi Nest');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500228, 1, 33555923)
     , (4500228, 2, 150994947)
     , (4500228, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500228, 2, 0x02820234, 120, -10, 0, -0.707107, 0, 0, -0.707107);
