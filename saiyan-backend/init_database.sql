-- ==========================================
-- SAIYAN GAME DATABASE - SCRIPT KHỞI TẠO
-- ==========================================
-- Chạy script này trong MySQL Workbench hoặc MySQL CLI
-- trước khi khởi động Spring Boot lần đầu tiên.
--
-- Lệnh chạy trong MySQL CLI:
--   mysql -u root -p < init_database.sql

-- 1. Tạo database (nếu chưa có)
CREATE DATABASE IF NOT EXISTS saiyan_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

-- 2. Chọn database để làm việc
USE saiyan_db;

-- ==========================================
-- BẢNG 1: users — Tài khoản xác thực
-- ==========================================
CREATE TABLE IF NOT EXISTS users (
    id            BIGINT       AUTO_INCREMENT PRIMARY KEY,
    username      VARCHAR(50)  NOT NULL UNIQUE         COMMENT 'Tên đăng nhập, duy nhất',
    email         VARCHAR(100) NOT NULL UNIQUE         COMMENT 'Email, duy nhất',
    password_hash VARCHAR(255) NOT NULL                COMMENT 'Mật khẩu đã băm BCrypt - KHÔNG lưu plaintext',
    created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Thời gian tạo tài khoản',
    status        TINYINT(1)   NOT NULL DEFAULT 1      COMMENT '1=active, 0=banned',

    INDEX idx_username (username),
    INDEX idx_email    (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
  COMMENT='Bảng tài khoản người chơi';

-- ==========================================
-- BẢNG 2: player_profiles — Hồ sơ nhân vật
-- ==========================================
CREATE TABLE IF NOT EXISTS player_profiles (
    id             BIGINT      AUTO_INCREMENT PRIMARY KEY,
    user_id        BIGINT      NOT NULL UNIQUE         COMMENT 'Khóa ngoại liên kết với users',
    character_name VARCHAR(50) NOT NULL DEFAULT 'Warrior' COMMENT 'Tên nhân vật hiển thị trong game',
    created_at     DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_profile_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE CASCADE   -- Xóa user thì xóa profile theo
        ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
  COMMENT='Hồ sơ nhân vật người chơi';

-- ==========================================
-- BẢNG 3: game_stats — Thống kê gameplay
-- ==========================================
CREATE TABLE IF NOT EXISTS game_stats (
    id                   BIGINT   AUTO_INCREMENT PRIMARY KEY,
    user_id              BIGINT   NOT NULL UNIQUE   COMMENT 'Khóa ngoại liên kết với users',
    play_count           INT      NOT NULL DEFAULT 0 COMMENT 'Số lần bắt đầu ván chơi',
    win_count            INT      NOT NULL DEFAULT 0 COMMENT 'Số lần đánh bại Boss',
    fastest_win_seconds  INT      NULL               COMMENT 'Thời gian thắng nhanh nhất (giây), NULL = chưa thắng',
    last_played_at       DATETIME NULL               COMMENT 'Lần cuối chơi game',
    updated_at           DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                         ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_stats_user
        FOREIGN KEY (user_id) REFERENCES users(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
  COMMENT='Thống kê gameplay của người chơi';

-- ==========================================
-- XÁC NHẬN KẾT QUẢ
-- ==========================================
SELECT 'Database saiyan_db đã được khởi tạo thành công!' AS result;
SHOW TABLES;
