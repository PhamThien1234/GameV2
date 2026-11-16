package com.saiyan.config;

import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.validation.FieldError;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;

import java.util.HashMap;
import java.util.Map;

/**
 * Xử lý lỗi tập trung cho toàn bộ API.
 * Trả về JSON thống nhất thay vì HTML error page mặc định của Spring.
 */
@RestControllerAdvice
public class GlobalExceptionHandler {

    /**
     * Xử lý lỗi validation (@Valid).
     * Khi input không hợp lệ (ví dụ: email sai định dạng, password quá ngắn).
     */
    @ExceptionHandler(MethodArgumentNotValidException.class)
    public ResponseEntity<Map<String, Object>> handleValidationErrors(
            MethodArgumentNotValidException ex) {

        Map<String, String> fieldErrors = new HashMap<>();
        for (FieldError error : ex.getBindingResult().getFieldErrors()) {
            fieldErrors.put(error.getField(), error.getDefaultMessage());
        }

        return ResponseEntity.badRequest().body(Map.of(
            "error", "VALIDATION_FAILED",
            "message", "Dữ liệu nhập vào không hợp lệ.",
            "fields", fieldErrors
        ));
    }

    /**
     * Xử lý lỗi chung không lường trước được.
     * Trả về thông báo an toàn, không lộ stack trace cho client.
     */
    @ExceptionHandler(Exception.class)
    public ResponseEntity<Map<String, Object>> handleGenericError(Exception ex) {
        // Log lỗi chi tiết ở phía server
        System.err.println("[ERROR] " + ex.getClass().getSimpleName() + ": " + ex.getMessage());

        return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).body(Map.of(
            "error", "SERVER_ERROR",
            "message", "Đã xảy ra lỗi phía server. Vui lòng thử lại sau."
        ));
    }
}
