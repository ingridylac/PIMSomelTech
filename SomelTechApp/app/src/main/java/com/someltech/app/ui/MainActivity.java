package com.someltech.app.ui;

import android.content.Intent;
import android.os.Bundle;
import android.widget.TextView;

import androidx.annotation.Nullable;

import com.someltech.app.R;

public class MainActivity extends BaseActivity {

    @Override
    protected void onCreate(@Nullable Bundle savedInstanceState) { // ⬅ coloquei o @Nullable aqui
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);
        setupBottomNav(R.id.nav_home);

        TextView txtBemVindo = findViewById(R.id.txtBemVindo);
        txtBemVindo.setText("Olá, cliente!");

        findViewById(R.id.btnAtalhoSuporte).setOnClickListener(v ->
                startActivity(new Intent(this, SupportActivity.class)));

        findViewById(R.id.btnAtalhoSegundaVia).setOnClickListener(v ->
                startActivity(new Intent(this, BillsActivity.class)));

        // opcional: alterar plano depois
        // findViewById(R.id.btnAtalhoAlterarPlano)...
    }
}
