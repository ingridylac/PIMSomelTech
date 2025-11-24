package com.someltech.app.ui;

import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import com.someltech.app.R;

public class ChangePasswordActivity extends BaseActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_change_password);
        setupBottomNav(R.id.nav_account);

        EditText edtNovaSenha = findViewById(R.id.edtNovaSenha);
        EditText edtConfirmaSenha = findViewById(R.id.edtConfirmaSenha);
        Button btnSalvarSenha = findViewById(R.id.btnSalvarSenha);

        btnSalvarSenha.setOnClickListener(v -> {
            String senha = edtNovaSenha.getText().toString();
            String confirma = edtConfirmaSenha.getText().toString();

            if (!senha.equals(confirma)) {
                Toast.makeText(this, "As senhas não coincidem", Toast.LENGTH_SHORT).show();
                return;
            }

            // TODO: atualizar senha no SQL Server via API
            Toast.makeText(this, "Senha alterada com sucesso (mock)", Toast.LENGTH_SHORT).show();
            finish();
        });
    }
}
