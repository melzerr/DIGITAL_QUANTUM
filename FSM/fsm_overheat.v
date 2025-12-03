module fsm_overheat (
    input clk, rst_n,
    input [7:0] temp_in,         // Suhu dari sensor DHT22/DS18B20
    input [7:0] thresh_low,      // Ambang bawah (misal 40°C)
    input [7:0] thresh_high,     // Ambang atas (misal 80°C)
    output reg [1:0] fan_speed,  // 00: off, 01: 50% PWM, 10: 100% PWM
    output reg alarm             // 1 kalau overheat
);

    // State define (relate ke mitigasi overheat)
    localparam NORMAL = 2'b00;
    localparam WARNING = 2'b01;
    localparam OVERHEAT = 2'b10;
    localparam COOLDOWN = 2'b11;  // State tambah buat hysteresis (hindari flip-flop)

    reg [1:0] state, next_state;

    always @(posedge clk or negedge rst_n) begin
        if (~rst_n) state <= NORMAL;
        else state <= next_state;
    end

    always @(*) begin
        alarm = 0;
        fan_speed = 2'b00;
        case (state)
            NORMAL: begin
                if (temp_in > thresh_high) next_state = OVERHEAT;
                else if (temp_in > thresh_low) next_state = WARNING;
                else next_state = NORMAL;
                fan_speed = 2'b00;
            end
            WARNING: begin
                if (temp_in > thresh_high) next_state = OVERHEAT;
                else if (temp_in <= thresh_low - 5) next_state = NORMAL;  // Hysteresis 5°C
                else next_state = WARNING;
                fan_speed = 2'b01;
            end
            OVERHEAT: begin
                if (temp_in <= thresh_high - 5) next_state = COOLDOWN;
                else next_state = OVERHEAT;
                fan_speed = 2'b10;
                alarm = 1;  // Buzzer on seperti jurnalmu
            end
            COOLDOWN: begin
                if (temp_in <= thresh_low) next_state = NORMAL;
                else if (temp_in > thresh_high) next_state = OVERHEAT;
                else next_state = WARNING;
                fan_speed = 2'b01;
            end
            default: next_state = NORMAL;
        endcase
    end

endmodule