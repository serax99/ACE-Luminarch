/* Luminarch: each part of the Olthoi armor has a flag, and so a timer, of its own. ACE shares one between the four difficulties.
   See quest-points.json, where these flags give points. */

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTailAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTailAdolescent', 72000, -1, 'Picked up Adolescent Brood Matron Tail', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTailAdolescent' WHERE `object_Id` = 24642 /* Adolescent Brood Matron Tail */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTailYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTailYoung', 72000, -1, 'Picked up Young Brood Matron Tail', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTailYoung' WHERE `object_Id` = 24643 /* Young Brood Matron Tail */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTailElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTailElder', 72000, -1, 'Picked up Brood Matron Elder Tail', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTailElder' WHERE `object_Id` = 24919 /* Brood Matron Elder Tail */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTailNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTailNymph', 72000, -1, 'Picked up Brood Matron Nymph Tail', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTailNymph' WHERE `object_Id` = 24920 /* Brood Matron Nymph Tail */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTarsusAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTarsusAdolescent', 72000, -1, 'Picked up Adolescent Brood Matron Tarsus', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTarsusAdolescent' WHERE `object_Id` = 24644 /* Adolescent Brood Matron Tarsus */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTarsusYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTarsusYoung', 72000, -1, 'Picked up Young Brood Matron Tarsus', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTarsusYoung' WHERE `object_Id` = 24645 /* Young Brood Matron Tarsus */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTarsusElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTarsusElder', 72000, -1, 'Picked up Brood Matron Elder Tarsus', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTarsusElder' WHERE `object_Id` = 24921 /* Brood Matron Elder Tarsus */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTarsusNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTarsusNymph', 72000, -1, 'Picked up Brood Matron Nymph Tarsus', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTarsusNymph' WHERE `object_Id` = 24922 /* Brood Matron Nymph Tarsus */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTibiaAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTibiaAdolescent', 72000, -1, 'Picked up Adolescent Brood Matron Tibia', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTibiaAdolescent' WHERE `object_Id` = 24646 /* Adolescent Brood Matron Tibia */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTibiaYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTibiaYoung', 72000, -1, 'Picked up Young Brood Matron Tibia', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTibiaYoung' WHERE `object_Id` = 24647 /* Young Brood Matron Tibia */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTibiaElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTibiaElder', 72000, -1, 'Picked up Brood Matron Elder Tibia', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTibiaElder' WHERE `object_Id` = 24923 /* Brood Matron Elder Tibia */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodMatronTibiaNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodMatronTibiaNymph', 72000, -1, 'Picked up Brood Matron Nymph Tibia', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodMatronTibiaNymph' WHERE `object_Id` = 24924 /* Brood Matron Nymph Tibia */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCarapaceAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCarapaceAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Carapace', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCarapaceAdolescent' WHERE `object_Id` = 24648 /* Adolescent Brood Queen Carapace */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCarapaceYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCarapaceYoung', 72000, -1, 'Picked up Young Brood Queen Carapace', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCarapaceYoung' WHERE `object_Id` = 24649 /* Young Brood Queen Carapace */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCarapaceElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCarapaceElder', 72000, -1, 'Picked up Brood Queen Elder Carapace', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCarapaceElder' WHERE `object_Id` = 24925 /* Brood Queen Elder Carapace */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCarapaceNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCarapaceNymph', 72000, -1, 'Picked up Brood Queen Nymph Carapace', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCarapaceNymph' WHERE `object_Id` = 24926 /* Brood Queen Nymph Carapace */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenClawAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenClawAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Claw', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenClawAdolescent' WHERE `object_Id` = 24650 /* Adolescent Brood Queen Claw */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenClawYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenClawYoung', 72000, -1, 'Picked up Young Brood Queen Claw', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenClawYoung' WHERE `object_Id` = 24651 /* Young Brood Queen Claw */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenClawElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenClawElder', 72000, -1, 'Picked up Brood Queen Elder Claw', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenClawElder' WHERE `object_Id` = 24927 /* Brood Queen Elder Claw */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenClawNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenClawNymph', 72000, -1, 'Picked up Brood Queen Nymph Claw', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenClawNymph' WHERE `object_Id` = 24928 /* Brood Queen Nymph Claw */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCrestAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCrestAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Crest', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCrestAdolescent' WHERE `object_Id` = 24652 /* Adolescent Brood Queen Crest */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCrestYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCrestYoung', 72000, -1, 'Picked up Young Brood Queen Crest', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCrestYoung' WHERE `object_Id` = 24653 /* Young Brood Queen Crest */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCrestElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCrestElder', 72000, -1, 'Picked up Brood Queen Elder Crest', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCrestElder' WHERE `object_Id` = 24929 /* Brood Queen Elder Crest */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenCrestNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenCrestNymph', 72000, -1, 'Picked up Brood Queen Nymph Crest', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenCrestNymph' WHERE `object_Id` = 24930 /* Brood Queen Nymph Crest */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenFemurAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenFemurAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Femur', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenFemurAdolescent' WHERE `object_Id` = 24654 /* Adolescent Brood Queen Femur */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenFemurYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenFemurYoung', 72000, -1, 'Picked up Young Brood Queen Femur', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenFemurYoung' WHERE `object_Id` = 24655 /* Young Brood Queen Femur */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenFemurElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenFemurElder', 72000, -1, 'Picked up Brood Queen Elder Femur', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenFemurElder' WHERE `object_Id` = 24931 /* Brood Queen Elder Femur */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenFemurNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenFemurNymph', 72000, -1, 'Picked up Brood Queen Nymph Femur', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenFemurNymph' WHERE `object_Id` = 24932 /* Brood Queen Nymph Femur */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenHeadAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenHeadAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Head', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenHeadAdolescent' WHERE `object_Id` = 24656 /* Adolescent Brood Queen Head */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenHeadYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenHeadYoung', 72000, -1, 'Picked up Young Brood Queen Head', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenHeadYoung' WHERE `object_Id` = 24657 /* Young Brood Queen Head */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenHeadElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenHeadElder', 72000, -1, 'Picked up Brood Queen Elder Head', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenHeadElder' WHERE `object_Id` = 24933 /* Brood Queen Elder Head */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenHeadNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenHeadNymph', 72000, -1, 'Picked up Brood Queen Nymph Head', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenHeadNymph' WHERE `object_Id` = 24934 /* Brood Queen Nymph Head */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenMetathoraxAdolescent';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenMetathoraxAdolescent', 72000, -1, 'Picked up Adolescent Brood Queen Metathorax', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenMetathoraxAdolescent' WHERE `object_Id` = 24658 /* Adolescent Brood Queen Metathorax */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenMetathoraxYoung';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenMetathoraxYoung', 72000, -1, 'Picked up Young Brood Queen Metathorax', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenMetathoraxYoung' WHERE `object_Id` = 24659 /* Young Brood Queen Metathorax */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenMetathoraxElder';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenMetathoraxElder', 72000, -1, 'Picked up Brood Queen Elder Metathorax', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenMetathoraxElder' WHERE `object_Id` = 24935 /* Brood Queen Elder Metathorax */ AND `type` = 33 /* Quest */;

DELETE FROM `quest` WHERE `name` = 'LumPickedUpBroodQueenMetathoraxNymph';
INSERT INTO `quest` (`name`, `min_Delta`, `max_Solves`, `message`, `last_Modified`)
VALUES ('LumPickedUpBroodQueenMetathoraxNymph', 72000, -1, 'Picked up Brood Queen Nymph Metathorax', '2026-12-26 00:00:00');
UPDATE `weenie_properties_string` SET `value` = 'LumPickedUpBroodQueenMetathoraxNymph' WHERE `object_Id` = 24936 /* Brood Queen Nymph Metathorax */ AND `type` = 33 /* Quest */;
