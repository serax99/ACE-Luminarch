-- Luminarch: the trophy of Glimmering Tusker Burrow. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500201;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500201, 'lum4500201-glimmeringtusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500201, 1, 128)
     , (4500201, 5, 100)
     , (4500201, 16, 1)
     , (4500201, 19, 0)
     , (4500201, 33, 1)
     , (4500201, 93, 1044)
     , (4500201, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500201, 22, True)
     , (4500201, 23, True)
     , (4500201, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500201, 45001, 125);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500201, 1, 'Glimmering Tusker Tusk')
     , (4500201, 16, 'A tusk from a Glimmering Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500201, 33, 'LumGlimmeringTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500201, 1, 33557838)
     , (4500201, 3, 536870932)
     , (4500201, 8, 100673056)
     , (4500201, 22, 872415275);
