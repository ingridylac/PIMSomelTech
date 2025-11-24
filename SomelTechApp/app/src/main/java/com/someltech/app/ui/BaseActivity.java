package com.someltech.app.ui;

import android.content.Intent;
import android.os.Bundle;

import androidx.annotation.IdRes;
import androidx.annotation.Nullable;
import androidx.appcompat.app.AppCompatActivity;

import com.google.android.material.bottomnavigation.BottomNavigationView;
import com.someltech.app.R;

public class BaseActivity extends AppCompatActivity {

    protected void setupBottomNav(@IdRes int selectedItemId) {
        BottomNavigationView bottomNav = findViewById(R.id.bottomNav);
        if (bottomNav == null) return;

        bottomNav.setOnItemSelectedListener(item -> {
            int id = item.getItemId();

            if (id == R.id.nav_home && !(this instanceof MainActivity)) {
                startActivity(new Intent(this, MainActivity.class));
                finish();
                return true;
            } else if (id == R.id.nav_bills && !(this instanceof BillsActivity)) {
                startActivity(new Intent(this, BillsActivity.class));
                finish();
                return true;
            } else if (id == R.id.nav_support && !(this instanceof SupportActivity)) {
                startActivity(new Intent(this, SupportActivity.class));
                finish();
                return true;
            } else if (id == R.id.nav_account && !(this instanceof AccountActivity)) {
                startActivity(new Intent(this, AccountActivity.class));
                finish();
                return true;
            }

            return true;
        });

        bottomNav.setSelectedItemId(selectedItemId);
    }
}
