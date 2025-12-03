`timescale 1ns/1ns

module tb_fsm_overheat();

    reg clk = 0;
    reg rst_n = 0;
    reg [7:0] temp_in;
    reg [7:0] thresh_low = 8'd40;
    reg [7:0] thresh_high = 8'd80;
    wire [1:0] fan_speed;
    wire alarm;

    fsm_overheat dut (
        .clk(clk), .rst_n(rst_n),
        .temp_in(temp_in),
        .thresh_low(thresh_low), .thresh_high(thresh_high),
        .fan_speed(fan_speed), .alarm(alarm)
    );

    always #5 clk = ~clk;

    initial begin
        $dumpfile("dump.vcd");
        $dumpvars(0, tb_fsm_overheat);

        rst_n = 0; #100;
        rst_n = 1; #50;

        // Simulasi seperti sensor DHT22: suhu naik-turun gradual + random
        temp_in = 8'd20; #200;   // Normal
        repeat(100) begin
            temp_in = temp_in + 1; #10;  // Naik gradual kayak overheat mesin
        end
        repeat(50) begin
            temp_in = $random % 120; #15;  // Random seperti fluktuasi real
        end
        repeat(100) begin
            temp_in = temp_in - 1; #10;  // Turun gradual
        end

        #300;
        $display("Simulasi selesai – cek waveform bro!");
        $finish;
    end

endmodule