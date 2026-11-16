package com.saiyan.entity;

import jakarta.persistence.*;
import lombok.Getter;
import lombok.NoArgsConstructor;
import lombok.Setter;
import org.hibernate.annotations.UpdateTimestamp;

import java.time.LocalDateTime;

/**
 * Entity ánh xạ với bảng `game_stats`.
 * Lưu thống kê gameplay: số lần chơi, số lần thắng, thời gian chiến thắng nhanh nhất.
 * Quan hệ 1-1 với User.
 */
@Entity
@Table(name = "game_stats")
@Getter @Setter @NoArgsConstructor
public class GameStats {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    /** Khóa ngoại liên kết với bảng users */
    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "user_id", nullable = false, unique = true)
    private User user;

    /**
     * Số lần bắt đầu ván chơi mới.
     * Tăng lên mỗi khi người chơi nhấn Play và vào MainScene.
     */
    @Column(name = "play_count", nullable = false)
    private Integer playCount = 0;

    /**
     * Số lần đánh bại Boss (chiến thắng).
     * Server tự tăng — client KHÔNG được gửi số này lên.
     */
    @Column(name = "win_count", nullable = false)
    private Integer winCount = 0;

    /**
     * Thời gian chiến thắng nhanh nhất tính bằng giây.
     * NULL nếu người chơi chưa thắng lần nào.
     * Chỉ cập nhật nếu thời gian mới nhỏ hơn kỷ lục cũ.
     */
    @Column(name = "fastest_win_seconds")
    private Integer fastestWinSeconds = null;

    /** Lần cuối cùng người chơi vào game */
    @Column(name = "last_played_at")
    private LocalDateTime lastPlayedAt;

    /** Tự động cập nhật mỗi khi row được UPDATE */
    @UpdateTimestamp
    @Column(name = "updated_at", nullable = false)
    private LocalDateTime updatedAt;

    // Constructor khởi tạo mặc định cho người chơi mới
    public GameStats(User user) {
        this.user = user;
        this.playCount = 0;
        this.winCount = 0;
        this.fastestWinSeconds = null;
    }

    /**
     * Ghi nhận chiến thắng mới.
     * Tự động tăng winCount và cập nhật kỷ lục thời gian nếu nhanh hơn.
     *
     * @param sessionSeconds thời gian hoàn thành ván (giây)
     * @return true nếu đây là kỷ lục mới
     */
    public boolean recordWin(int sessionSeconds) {
        this.winCount++;
        boolean isNewRecord = false;

        if (this.fastestWinSeconds == null || sessionSeconds < this.fastestWinSeconds) {
            this.fastestWinSeconds = sessionSeconds;
            isNewRecord = true;
        }

        return isNewRecord;
    }

    /**
     * Bắt đầu ván chơi mới: tăng playCount và cập nhật lastPlayedAt.
     */
    public void startNewSession() {
        this.playCount++;
        this.lastPlayedAt = LocalDateTime.now();
    }
}
