package com.someltech.app.ui;

import android.os.Bundle;

import com.someltech.app.R;

public class BillPaymentActivity extends BaseActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_bill_payment);
        setupBottomNav(R.id.nav_bills);
    }
}
