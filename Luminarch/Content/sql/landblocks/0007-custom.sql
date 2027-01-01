DELETE FROM `landblock_instance` WHERE `guid` BETWEEN 0x70007E00 AND 0x70007FFF;

INSERT INTO `landblock_instance` (`guid`, `weenie_Class_Id`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`, `is_Link_Child`, `last_Modified`)
VALUES (0x70007E00, 4500000, 0x00070145, 70.59583, -75.2619, 0.006501, -0.002776, 0, 0, 0.999996, False, '2027-01-01 05:23:46'); /* Arcane Guardian */
/* @teleloc 0x00070145 [70.595833 -75.261902 0.006501] -0.002776 0.000000 0.000000 0.999996 */
