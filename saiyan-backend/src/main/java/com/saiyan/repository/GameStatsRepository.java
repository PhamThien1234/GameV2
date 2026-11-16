package com.saiyan.repository;

import com.saiyan.entity.GameStats;
import com.saiyan.entity.User;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.util.Optional;

/**
 * Repository truy cập bảng `game_stats`.
 */
@Repository
public interface GameStatsRepository extends JpaRepository<GameStats, Long> {

    /** Tìm thống kê của một User cụ thể */
    Optional<GameStats> findByUser(User user);

    /** Tìm thống kê theo userId */
    Optional<GameStats> findByUserId(Long userId);
}
