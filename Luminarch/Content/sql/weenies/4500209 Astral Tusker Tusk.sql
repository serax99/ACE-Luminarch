-- Luminarch: the trophy of Astral Tusker Habitat. Property 45001 is the Radiance that comes with the reward
DELETE FROM `weenie` WHERE `class_Id` = 4500209;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500209, 'lum4500209-astraltusk', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500209, 1, 128)
     , (4500209, 5, 100)
     , (4500209, 16, 1)
     , (4500209, 19, 0)
     , (4500209, 33, 1)
     , (4500209, 93, 1044)
     , (4500209, 114, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500209, 22, True)
     , (4500209, 23, True)
     , (4500209, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500209, 45001, 3750);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500209, 1, 'Astral Tusker Tusk')
     , (4500209, 16, 'A tusk from an Astral Tusker. Brighteyes, the tailor at 2.2N 95.6E in Oolutanga''s Refuge on Aphus Lassel, collects these.')
     , (4500209, 33, 'LumAstralTuskPickUp');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500209, 1, 33557838)
     , (4500209, 3, 536870932)
     , (4500209, 8, 100673056)
     , (4500209, 22, 872415275);
