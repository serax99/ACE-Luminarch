-- Luminarch: the trophy of Searing Tusker Cave. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500205;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500205, 'lum4500205-searingtusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500205, 1, 128)
     , (4500205, 5, 100)
     , (4500205, 16, 1)
     , (4500205, 19, 0)
     , (4500205, 33, 1)
     , (4500205, 93, 1044)
     , (4500205, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500205, 22, True)
     , (4500205, 23, True)
     , (4500205, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500205, 45001, 750);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500205, 1, 'Searing Tusker Tusk')
     , (4500205, 16, 'A tusk from a Searing Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500205, 33, 'LumSearingTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500205, 1, 33557838)
     , (4500205, 3, 536870932)
     , (4500205, 8, 100673056)
     , (4500205, 22, 872415275);
