package com.someltech.app.ui;

import android.os.Bundle;
import android.widget.Button;
import android.widget.Toast;

import com.someltech.app.R;

public class ChangeDueDateActivity extends BaseActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_change_due_date);
        setupBottomNav(R.id.nav_account);

        Button btnDia1 = findViewById(R.id.btnDia1);
        Button btnDia8 = findViewById(R.id.btnDia8);
        Button btnDia12 = findViewById(R.id.btnDia12);
        Button btnDia15 = findViewById(R.id.btnDia15);
        Button btnDia20 = findViewById(R.id.btnDia20);
        Button btnDia30 = findViewById(R.id.btnDia30);

        Button[] botoes = {btnDia1, btnDia8, btnDia12, btnDia15, btnDia20, btnDia30};

        for (Button b : botoes) {
            b.setOnClickListener(v -> {
                String dia = b.getText().toString();
                // TODO: salvar dia no SQL Server via API
                Toast.makeText(this, "Vencimento alterado para dia " + dia + " (mock)", Toast.LENGTH_SHORT).show();
                finish();
            });
        }
    }
}
