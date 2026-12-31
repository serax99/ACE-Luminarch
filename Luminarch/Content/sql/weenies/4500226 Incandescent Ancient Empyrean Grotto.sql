-- Luminarch: leads to our version of this dungeon, landblock 027C in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500226;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500226, 'lum4500226-incandescentancientempyreangrotto', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500226, 1, 65536)
     , (4500226, 16, 32)
     , (4500226, 93, 3084)
     , (4500226, 111, 49)
     , (4500226, 133, 4)
     , (4500226, 45001, 2)
     , (4500226, 45002, 60)
     , (4500226, 45003, 375);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500226, 1, True)
     , (4500226, 11, False)
     , (4500226, 12, True)
     , (4500226, 13, True)
     , (4500226, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500226, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500226, 1, 'Incandescent Ancient Empyrean Grotto');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500226, 1, 33555926)
     , (4500226, 2, 150994947)
     , (4500226, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500226, 2, 0x027C01B0, 40, 0, 0.1, 0, 0, 0, -1);
