USE `ace_shard`;

/* Our gems, cores, essences and slayer stones that looked like others have pictures of their own now. An item keeps the picture it was made with, so this changes the ones that players have */
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100688555 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500127);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100671527 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500128);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100667447 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500401, 4500521, 4500541, 4500561, 4500581, 4500601);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670492 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500411, 4500419);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670068 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500515, 4500555, 4500595);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100671031 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500516, 4500556, 4500596);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670495 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500412, 4500416, 4500418);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100671033 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500522, 4500562, 4500602);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100671028 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500523, 4500563, 4500603);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670040 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500524, 4500564, 4500604);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670496 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500413);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100672169 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500537, 4500577);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670396 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500414, 4500415);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100670489 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500417, 4500420);
UPDATE `biota_properties_d_i_d` d JOIN `biota` b ON b.`id` = d.`object_Id` SET d.`value` = 100674865 WHERE d.`type` = 8 AND b.`weenie_Class_Id` IN (4500112, 4500142, 4500162, 4500182);

/* The background is the tier */
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670255 FROM `biota` WHERE `weenie_Class_Id` IN (4500411, 4500515, 4500516) ON DUPLICATE KEY UPDATE `value` = 100670255;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100667860 FROM `biota` WHERE `weenie_Class_Id` IN (4500412, 4500521, 4500522, 4500523, 4500524) ON DUPLICATE KEY UPDATE `value` = 100667860;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670252 FROM `biota` WHERE `weenie_Class_Id` IN (4500413, 4500537) ON DUPLICATE KEY UPDATE `value` = 100670252;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100667891 FROM `biota` WHERE `weenie_Class_Id` IN (4500414, 4500541) ON DUPLICATE KEY UPDATE `value` = 100667891;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100667850 FROM `biota` WHERE `weenie_Class_Id` IN (4500415, 4500555, 4500556) ON DUPLICATE KEY UPDATE `value` = 100667850;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670253 FROM `biota` WHERE `weenie_Class_Id` IN (4500416, 4500561, 4500562, 4500563, 4500564) ON DUPLICATE KEY UPDATE `value` = 100670253;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670254 FROM `biota` WHERE `weenie_Class_Id` IN (4500417, 4500577) ON DUPLICATE KEY UPDATE `value` = 100670254;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670213 FROM `biota` WHERE `weenie_Class_Id` IN (4500418, 4500581) ON DUPLICATE KEY UPDATE `value` = 100670213;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100678655 FROM `biota` WHERE `weenie_Class_Id` IN (4500419, 4500595, 4500596) ON DUPLICATE KEY UPDATE `value` = 100678655;
INSERT INTO `biota_properties_d_i_d` (`object_Id`, `type`, `value`) SELECT `id`, 52, 100670214 FROM `biota` WHERE `weenie_Class_Id` IN (4500420, 4500601, 4500602, 4500603, 4500604) ON DUPLICATE KEY UPDATE `value` = 100670214;
