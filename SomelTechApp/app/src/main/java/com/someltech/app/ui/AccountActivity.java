package com.someltech.app.ui;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Switch;
import android.widget.TextView;

import com.someltech.app.R;

public class AccountActivity extends BaseActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_account);
        setupBottomNav(R.id.nav_account);

        TextView txtAlterarSenha = findViewById(R.id.txtAlterarSenha);
        TextView txtAlterarVencimento = findViewById(R.id.txtAlterarVencimento);
        Switch swBiometria = findViewById(R.id.switchBiometria);
        Switch swNotificacoes = findViewById(R.id.switchNotificacoes);

        txtAlterarSenha.setOnClickListener(v ->
                startActivity(new Intent(this, ChangePasswordActivity.class)));

        txtAlterarVencimento.setOnClickListener(v ->
                startActivity(new Intent(this, ChangeDueDateActivity.class)));

        // TODO: salvar preferências de biometria / notificação depois
    }
}
