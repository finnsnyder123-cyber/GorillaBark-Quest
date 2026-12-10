package com.gorillabark.quest

import android.app.Activity
import android.os.Bundle
import android.graphics.Color
import android.graphics.Typeface
import android.view.Gravity
import android.widget.Button
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.Switch
import android.widget.TextView

class MainActivity : Activity() {
    private val bg = Color.rgb(17, 13, 27)
    private val panel = Color.rgb(31, 24, 46)
    private val purple = Color.rgb(153, 83, 255)
    private val textColor = Color.rgb(245, 240, 255)
    private lateinit var pageArea: LinearLayout
    private lateinit var status: TextView
    private val prefs by lazy { getSharedPreferences("gorillabark_settings", MODE_PRIVATE) }

    private fun dp(value: Int): Int =
        (value * resources.displayMetrics.density).toInt()

    private fun label(value: String, size: Float) = TextView(this).apply {
        text = value
        textSize = size
        setTextColor(textColor)
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        window.statusBarColor = bg
        window.navigationBarColor = bg
        buildScreen()
        showPage("Home")
    }

    private fun buildScreen() {
        val root = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
            setBackgroundColor(bg)
            setPadding(dp(18), dp(18), dp(18), dp(18))
        }
        val sidebar = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setBackgroundColor(panel)
            setPadding(dp(12), dp(12), dp(12), dp(12))
        }
        root.addView(sidebar, LinearLayout.LayoutParams(dp(190), -1))
        sidebar.addView(label("GORILLA\nBARK", 25f).apply {
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(purple)
            gravity = Gravity.CENTER
            setPadding(0, dp(8), 0, dp(22))
        })
        listOf("Home", "Visual", "Movement", "Player", "Experimental", "Config").forEach { name ->
            sidebar.addView(Button(this).apply {
                text = name
                isAllCaps = false
                setTextColor(textColor)
                setBackgroundColor(panel)
                setOnClickListener { showPage(name) }
            }, LinearLayout.LayoutParams(-1, dp(54)))
        }
        val main = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(20), dp(8), dp(8), dp(8))
        }
        root.addView(main, LinearLayout.LayoutParams(0, -1, 1f))
        main.addView(label("GorillaBark Quest", 28f).apply {
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(purple)
        })
        status = label("Standalone Quest interface • v0.1.0", 14f)
        main.addView(status)
        val scroll = ScrollView(this)
        pageArea = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(0, dp(18), 0, dp(12))
        }
        scroll.addView(pageArea)
        main.addView(scroll, LinearLayout.LayoutParams(-1, 0, 1f))
        setContentView(root)
    }

    private fun showPage(page: String) {
        pageArea.removeAllViews()
        pageArea.addView(label(page, 24f).apply {
            typeface = Typeface.DEFAULT_BOLD
            setPadding(0, 0, 0, dp(14))
        })
        when (page) {
            "Home" -> {
                addInfo("Welcome", "This is the first standalone Quest build of GorillaBark.")
                addInfo("Status", "UI prototype only. It does not connect to or modify Gorilla Tag.")
                addInfo("Next milestone", "Add controller-friendly navigation and local preferences.")
            }
            "Config" -> {
                addInfo("Settings", "Preferences are currently temporary and reset when the app closes.")
                addToggle("Large text")
                addToggle("Reduce animations")
                addToggle("Left-handed layout")
            }
            "Experimental" -> {
                addInfo("Experimental features", "These are interface test switches, not gameplay modifications.")
                addToggle("Experimental panel")
                addToggle("Debug labels")
            }
            else -> {
                addInfo("$page options", "These are placeholder controls for the standalone prototype.")
                addToggle("Enable $page demo option")
                addToggle("Show $page status")
            }
        }
    }

    private fun addInfo(title: String, detail: String) {
        val card = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setBackgroundColor(panel)
            setPadding(dp(16), dp(14), dp(16), dp(14))
        }
        card.addView(label(title, 17f).apply { typeface = Typeface.DEFAULT_BOLD })
        card.addView(label(detail, 14f).apply { setPadding(0, dp(6), 0, 0) })
        pageArea.addView(card, LinearLayout.LayoutParams(-1, -2).apply {
            bottomMargin = dp(12)
        })
    }

    private fun addToggle(title: String) {
        val key = title.lowercase().replace(Regex("[^a-z0-9]+"), "_").trim('_')
        val toggle = Switch(this).apply {
            text = title
            textSize = 16f
            setTextColor(textColor)
            setPadding(dp(12), dp(8), dp(12), dp(8))
            isChecked = prefs.getBoolean(key, false)
        }
        toggle.setOnCheckedChangeListener { _, checked ->
            prefs.edit().putBoolean(key, checked).apply()
            status.text = "$title: ${if (checked) "ON" else "OFF"} • saved locally"
        }
        pageArea.addView(toggle, LinearLayout.LayoutParams(-1, -2).apply {
            bottomMargin = dp(8)
        })
    }
}
