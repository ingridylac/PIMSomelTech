package com.someltech.app.ui;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;

import com.someltech.app.R;

public class BillsActivity extends BaseActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_bills);
        setupBottomNav(R.id.nav_bills);

        Button btnPagarAgora = findViewById(R.id.btnPagarAgora);
        Button btnConfigFatura = findViewById(R.id.btnConfigFatura);

        btnPagarAgora.setOnClickListener(v ->
                startActivity(new Intent(this, BillPaymentActivity.class)));

        btnConfigFatura.setOnClickListener(v ->
                startActivity(new Intent(this, DigitalInvoiceActivity.class)));
    }
}
