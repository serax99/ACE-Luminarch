-- Luminarch: leads to our version of this dungeon, landblock 586E in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500230;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500230, 'lum4500230-resplendentolthoimound', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500230, 1, 65536)
     , (4500230, 16, 32)
     , (4500230, 93, 3084)
     , (4500230, 111, 49)
     , (4500230, 133, 4)
     , (4500230, 45001, 2)
     , (4500230, 45002, 145)
     , (4500230, 45003, 1325);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500230, 1, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500230, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500230, 1, 'Resplendent Olthoi Mound');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500230, 1, 33555925)
     , (4500230, 2, 150994947)
     , (4500230, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500230, 2, 0x586E041E, 69.86, -45.17, 0.005, 1, 0, 0, 0);
